import { z } from 'zod';

export const outboundOrderFormSchema = z.object({
  customerId: z.string().min(1, { message: 'Vui lòng chọn khách hàng' }),
  code: z.string().min(1, { message: 'Vui lòng nhập mã phiếu xuất' }),
  status: z.number().optional(),
  totalAmount: z.number().optional(),
  shippingAddress: z.string().optional(),
  shippedDate: z.string().optional(),
  note: z.string().optional(),
  createdById: z.string().optional(),
  approvedById: z.string().optional(),
  file: z
    .any()
    .refine((file) => file instanceof File || file === undefined, {
      message: 'Vui lòng chọn file hợp lệ',
    })
    .optional(),
});

export type OutboundOrderFormValues = z.infer<typeof outboundOrderFormSchema>;
