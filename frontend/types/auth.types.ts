// For Login

// This file enable us not to make a mistake. Because whenever a code is written and a mistake is made,
// this typescript can return an error and we can easily find the mistake and correct it., 
export interface LoginRequest{
    email: string
    password: string
    rememberMe: boolean
};

export interface RegisterRequest{
  firstName: string;
  lastName: string;
  email: string;
  userName: string;
  password: string;
  confirmPassword: string;
  dateOfBirth?: string;
  gender?: string;
}

export interface User{
    id: string;
    firstName: string;
    lastName: string;
    fullName: string;
    email: string;
    userName: string;
    dateOfBirth?: string;
    gender?: string;
    height?: number;
    weight?: number;
    bmi?: number;
    age?: number;
    createdAt: string;
}

export interface AuthResponse{
  token : string;
  expiresAt: string;
  user: User;
  message: string;
}

export interface ErrorResponse{
  message: string;
  errors?: string[];
}


