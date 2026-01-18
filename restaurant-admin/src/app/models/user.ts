export interface User {
  id?: number;
  fullName: string;
  email: string;
  roleId: number;
  roleName?: string;
  isActive?: boolean;
}
export interface UserCreateDto {
  fullName: string;
  email: string;
  password: string;
  roleId: number;
}

export interface UserUpdateDto {
  id: number;
  fullName: string;
  email: string;
  password?: string;
  roleId: number;
  isActive?: boolean;
}
