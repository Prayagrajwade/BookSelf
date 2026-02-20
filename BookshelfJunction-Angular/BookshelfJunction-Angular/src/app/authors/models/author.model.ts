export interface Author {
  id: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  bio: string;
  birthDate: string;
  createdAt: string;
}

export interface CreateAuthorRequest {
  firstName: string;
  lastName: string;
  email: string;
  bio: string;
  birthDate: string;
}
