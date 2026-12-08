import { httpRequest } from '../../../shared/api/httpClient';
import type {
    LoginRequest,
    LoginResponse,
    MemberProfileDto,
    RegisterRequest,
    RegisterResponse,
    UpdateProfileRequest,
} from '../types/auth.types';

export const authApi = {
    register: (data: RegisterRequest) =>
        httpRequest<RegisterResponse>('/members', {
            method: 'POST',
            body: data,
        }),

    login: (data: LoginRequest) =>
        httpRequest<LoginResponse>('/members/login', {
            method: 'POST',
            body: data,
        }),

    getMember: (id: string) =>
        httpRequest<MemberProfileDto>(`/members/${id}`),

    updateProfile: (id: string, data: UpdateProfileRequest) =>
        httpRequest<MemberProfileDto>(`/members/${id}`, {
            method: 'PUT',
            body: data,
        }),
};