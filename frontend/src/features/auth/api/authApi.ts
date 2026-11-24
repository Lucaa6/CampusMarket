import { httpRequest } from '../../../shared/api/httpClient';
import type {
    LoginRequest,
    LoginResponse,
    RegisterRequest,
    RegisterResponse,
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
};