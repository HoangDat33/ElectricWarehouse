import { z } from 'zod';

export const internalTransferFormSchema = z.object({
    id: z.string().uuid().optional(), // optional nếu là tạo mới
    code: z.string().min(1, 'Mã phiếu không được để trống'),
    status: z.number().optional(), // có thể mặc định là 0 khi tạo mới
    transferDate: z.coerce.date({ required_error: 'Vui lòng chọn ngày chuyển' }),
    createdByID: z.string().uuid({ message: 'Người tạo không hợp lệ' }).optional(), // server tự set?
    approvedBy: z.string().uuid({ message: 'Người duyệt không hợp lệ' }).nullable().optional(),
    note: z.string().optional(),
    productID: z.string().uuid({ message: 'Sản phẩm không hợp lệ' }).optional(),
    formZoneID: z.string().uuid({ message: 'Kho xuất không hợp lệ' }).optional(),
    toZoneID: z.string().uuid({ message: 'Kho nhập không hợp lệ' }).optional(),
    quantity: z
      .number({ required_error: 'Số lượng là bắt buộc' })
      .min(1, 'Số lượng phải lớn hơn 0').optional(),
    itemNote: z.string().optional(),
    statusItem: z.number().optional(), // có thể mặc định là 0 khi tạo mới
    file: z
      .any()
      .refine((file) => file instanceof File || file === undefined, {
        message: 'Vui lòng chọn file hợp lệ',
      })
      .optional(),
  });

export type InternalTransferFormValues = z.infer<typeof internalTransferFormSchema>;
