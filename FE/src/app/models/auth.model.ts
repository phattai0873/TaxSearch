// src/app/models/auth.model.ts
export interface AuthRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  password: string;
  email?: string;
  fullName?: string;
  dateOfBirth?: string;
  userType?: 'Personal' | 'Business';
}

export interface AuthResponse {
  token: string;
  username: string;
  role: string;
  userType: 'Personal' | 'Business';
  expiresAt: Date;
}
