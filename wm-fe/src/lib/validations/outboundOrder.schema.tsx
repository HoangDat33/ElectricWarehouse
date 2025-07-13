import { z } from 'zod';

export const outboundOrderFormSchema = z.object({
  customerId: z.string().min(1, { message: 'Vui lòng chọn khách hàng' }),
  code: z.string().min(1, { message: 'Vui lòng nhập mã phiếu xuất' }),
  status: z.number().optional(),
  totalAmount: z.string().min(1, {
    message: 'Vui lòng điền tổng số tiền.',
  }),
  shippingAddress: z.string().optional(),
  shippedDate: z.string().min(1, {
    message: 'Vui lòng chọn ngày giao hàng.',
  }),
  note: z.string().optional(),
  createdById: z.string().optional(),
  approvedById: z.string().optional(),
  file: z
    .any()
    .refine((file) => file instanceof File || file === undefined, {
      message: 'Vui lòng chọn file hợp lệ',
    })
    .optional(),
  productSerialNumber: z.string().optional(),
  zoneId: z.string().optional(),
  quantity: z.string().optional(),
});

export type OutboundOrderFormValues = z.infer<typeof outboundOrderFormSchema>;

export const outboundOrderItemFormSchema = z.object({
  outboundOrderId: z.string().optional(),
  productSerialNumber: z.string().min(1, { message: 'Vui lòng chọn sản phẩm' }),
  zoneId: z.string().min(1, { message: 'Vui lòng chọn vị trí' }),
  quantity: z
    .string()
    .min(1, { message: 'Vui lòng nhập số lượng' })
    .refine((val) => !isNaN(Number(val)) && Number(val) > 0, {
      message: 'Số lượng phải là số lớn hơn 0',
    }),
  file: z
    .any()
    .refine((file) => file instanceof File || file === undefined, {
      message: 'Vui lòng chọn file hợp lệ',
    }).optional()
});

export type OutboundOrderItemFormValues = z.infer<typeof outboundOrderItemFormSchema>;
