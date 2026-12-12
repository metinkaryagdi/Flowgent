import { describe, expect, it, vi } from 'vitest';
import { moveIssueBetweenSprints, SprintMoveError, type SprintMembershipApi } from './sprintAssignment';

function fakeApi(overrides: Partial<SprintMembershipApi> = {}) {
    const calls: string[] = [];
    const api: SprintMembershipApi = {
        addIssue: vi.fn(async (sprintId: string, issueId: string) => { calls.push(`add ${sprintId} ${issueId}`); }),
        removeIssue: vi.fn(async (sprintId: string, issueId: string) => { calls.push(`remove ${sprintId} ${issueId}`); }),
        ...overrides,
    };
    return { api, calls };
}

describe('moveIssueBetweenSprints', () => {
    it('adds a backlog issue to a sprint', async () => {
        const { api, calls } = fakeApi();

        await expect(moveIssueBetweenSprints(api, 'i1', null, 's1')).resolves.toBe('s1');
        expect(calls).toEqual(['add s1 i1']);
    });

    it('moves an issue back to the backlog', async () => {
        const { api, calls } = fakeApi();

        await expect(moveIssueBetweenSprints(api, 'i1', 's1', null)).resolves.toBeNull();
        expect(calls).toEqual(['remove s1 i1']);
    });

    it('moves between sprints by removing from the old one before adding to the new one', async () => {
        const { api, calls } = fakeApi();

        await expect(moveIssueBetweenSprints(api, 'i1', 's1', 's2')).resolves.toBe('s2');
        expect(calls).toEqual(['remove s1 i1', 'add s2 i1']);
    });

    it('does nothing when the sprint does not change', async () => {
        const { api, calls } = fakeApi();

        await expect(moveIssueBetweenSprints(api, 'i1', 's1', 's1')).resolves.toBe('s1');
        expect(calls).toEqual([]);
    });

    it('reports the issue as still in the old sprint when removing fails', async () => {
        const { api } = fakeApi({ removeIssue: vi.fn().mockRejectedValue(new Error('500')) });

        const error = await moveIssueBetweenSprints(api, 'i1', 's1', 's2').catch((e: unknown) => e);

        expect(error).toBeInstanceOf(SprintMoveError);
        expect((error as SprintMoveError).confirmedSprintId).toBe('s1');
        expect(api.addIssue).not.toHaveBeenCalled();
    });

    it('reports the issue as in the backlog when the add fails after the remove succeeded', async () => {
        const { api } = fakeApi({ addIssue: vi.fn().mockRejectedValue(new Error('409')) });

        const error = await moveIssueBetweenSprints(api, 'i1', 's1', 's2').catch((e: unknown) => e);

        expect(error).toBeInstanceOf(SprintMoveError);
        expect((error as SprintMoveError).confirmedSprintId).toBeNull();
    });
});
