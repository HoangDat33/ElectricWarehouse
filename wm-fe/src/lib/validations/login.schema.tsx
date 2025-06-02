import { z } from 'zod';

export const loginFormSchema = z.object({
  email: z
    .string()
    .min(2, { message: 'Vui lòng nhập địa chỉ email hợp lệ' }),
  password: z
    .string()
    .min(6, { message: 'Mật khẩu phải có ít nhất 6 ký tự' })
});

export type LoginFormValues = z.infer<typeof loginFormSchema>;
