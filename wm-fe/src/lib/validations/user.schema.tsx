import { z } from 'zod';

export const userFormSchema = z.object({
  id: z.string().min(1, { message: 'ID người dùng không thể thiếu' }),
  username: z.string().min(1, { message: 'Vui lòng nhập tên đăng nhập' }),
  email: z.string().email({ message: 'Vui lòng nhập địa chỉ email hợp lệ' }),
  fullName: z.string().optional(),
  phone: z.string().optional(),
  roleName: z.string().optional(),
  roleId: z.string().optional(),
  status: z.string().optional(),
  zone: z.array(z.string()).optional(),
});

export type UserFormValues = z.infer<typeof userFormSchema>;
