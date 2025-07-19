import { z } from 'zod';

export const customerFormSchema = z.object({
  name: z.string().min(2, { message: 'Tên phải có nhiều hơn 2 kí tự.' }),
  email: z.string().email({ message: 'Email không hợp lệ.' }),
  phone: z.string().min(8, { message: 'Số điện thoại phải có ít nhất 8 kí tự.' }),
  address: z.string().min(5, { message: 'Địa chỉ phải có ít nhất 5 kí tự.' }),
  contactPerson: z.string().min(2, { message: 'Người liên hệ phải có ít nhất 2 kí tự.' }),
  customerCode: z.string().min(2, { message: 'Mã khách hàng phải có ít nhất 2 kí tự.' }),
  taxCode: z.string().min(5, { message: 'Mã số thuế phải có ít nhất 5 kí tự.' }),
  customerType: z.number({ required_error: 'Loại khách hàng là bắt buộc.' }),
  isActive: z.boolean(),
  note: z.string().optional(),
  createdAt: z.string().optional(),
  updatedAt: z.string().optional(),
  deletedAt: z.string().optional(),
});

export type CustomerFormValues = z.infer<typeof customerFormSchema>; 