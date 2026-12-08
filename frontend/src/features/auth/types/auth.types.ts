export interface RegisterRequest {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
}

export interface RegisterResponse {
    id: string;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    token: string;
    memberId?: string;
    email?: string;
    firstName?: string;
}

export interface AuthUser {
    id: string;
    email: string;
    firstName?: string;
}

export interface MemberProfileDto {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    registeredAt: string;
}

export interface UpdateProfileRequest {
    firstName: string;
    lastName: string;
    email: string;
    password?: string;
}