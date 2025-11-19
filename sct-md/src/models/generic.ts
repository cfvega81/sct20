export class GenericResponse {
    data?: any;
    status: boolean;
    message: string;
}

export class RealGenericResponse<T> {
    data?: T;
    status: boolean;
    message: string;
}