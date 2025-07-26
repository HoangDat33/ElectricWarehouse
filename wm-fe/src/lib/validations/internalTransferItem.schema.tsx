import { z } from 'zod';

export const internalTransferItemFormSchema = z.object({
  productID: z.string().uuid({ message: 'Sản phẩm không hợp lệ' }),
  formZoneID: z.string().uuid({ message: 'Kho xuất không hợp lệ' }),
  toZoneID: z.string().uuid({ message: 'Kho nhập không hợp lệ' }),
  quantity: z
    .number({ required_error: 'Số lượng là bắt buộc' })
    .min(1, 'Số lượng phải lớn hơn 0'),
  itemNote: z.string().optional(),
});

export type InternalTransferItemFormValues = z.infer<typeof internalTransferItemFormSchema>;
