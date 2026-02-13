export interface UserReadDto {
  id: number;
  name: string;
  email: string;
  createdAt: string;
}

export interface UserCreateDto {
  name: string;
  email: string;
}
