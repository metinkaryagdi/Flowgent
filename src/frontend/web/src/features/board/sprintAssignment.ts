export interface SprintMembershipApi {
    addIssue: (sprintId: string, issueId: string) => Promise<unknown>;
    removeIssue: (sprintId: string, issueId: string) => Promise<unknown>;
}

/** Thrown when a move fails part-way; carries the sprint the server actually has the issue in. */
export class SprintMoveError extends Error {
    readonly confirmedSprintId: string | null;

    constructor(confirmedSprintId: string | null, cause: unknown) {
        super('Sprint assignment failed', { cause });
        this.name = 'SprintMoveError';
        this.confirmedSprintId = confirmedSprintId;
    }
}

/**
 * Moves an issue from one sprint (or the backlog, `null`) to another (or the backlog).
 *
 * sprint-service refuses to add an issue that still belongs to another sprint, so a move
 * is "remove from the old one, then add to the new one". If the second call fails the
 * issue is already out of the old sprint, which is why the error reports where the issue
 * really is instead of the caller assuming nothing changed.
 */
export async function moveIssueBetweenSprints(
    api: SprintMembershipApi,
    issueId: string,
    fromSprintId: string | null,
    toSprintId: string | null,
): Promise<string | null> {
    let confirmedSprintId = fromSprintId;
    if (fromSprintId === toSprintId) return confirmedSprintId;

    try {
        if (fromSprintId) {
            await api.removeIssue(fromSprintId, issueId);
            confirmedSprintId = null;
        }
        if (toSprintId) {
            await api.addIssue(toSprintId, issueId);
            confirmedSprintId = toSprintId;
        }
        return confirmedSprintId;
    } catch (error) {
        throw new SprintMoveError(confirmedSprintId, error);
    }
}
