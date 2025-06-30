// Định nghĩa các models ở đây để parse dữ liệu nhé
// Ví dụ: Product, User, Customer, ...

export type Zone = {
    id: string;
    name: string;
    description: string;
    capacity: number;
    status: number;
};

export type User = {
    id: string;
    username: string;
    email: string;
    fullName: string;
    phone: string;
    roleName: string;
    status: number;
    zone: Zone;
    createdAt: string; // hoặc Date nếu bạn parse
    updatedAt: string; // hoặc Date nếu bạn parse
    deletedAt: string | null; // nullable
};

export type Role = {
    id: string,
    name: string;
    description: string;
    createdAt: string; // hoặc Date nếu bạn parse
    updatedAt: string; // hoặc Date nếu bạn parse
    deletedAt: string | null; // nullable
}
