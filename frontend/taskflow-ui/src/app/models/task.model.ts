export type TaskStatus = 'Pending' | 'InProgress' | 'Done';

export interface TaskReadDto {
  id: number;
  title: string;
  description?: string | null;
  status: TaskStatus;
  assignedUserId: number;
  assignedUserName: string;
  createdAt: string;
  additionalDataJson?: string | null;
}

export interface TaskCreateDto {
  title: string;
  description?: string | null;
  assignedUserId: number;
  additionalDataJson?: string | null;
}

