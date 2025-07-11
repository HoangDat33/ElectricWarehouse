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
  productId: z.string().optional(),
  zoneId: z.string().optional(),
  quantity: z.string().optional(),
  unitPrize: z.string().optional(),
  batchNumber: z.string().optional(),
  warrantyPeriod: z.string().optional(),
});

export type OutboundOrderFormValues = z.infer<typeof outboundOrderFormSchema>;

export const outboundOrderItemFormSchema = z.object({
  outboundOrderId: z.string().optional(),
  productId: z.string().min(1, { message: 'Vui lòng chọn sản phẩm' }),
  zoneId: z.string().min(1, { message: 'Vui lòng chọn vị trí' }),
  quantity: z
    .string()
    .min(1, { message: 'Vui lòng nhập số lượng' })
    .refine((val) => !isNaN(Number(val)) && Number(val) > 0, {
      message: 'Số lượng phải là số lớn hơn 0',
    }),
  unitPrize: z
    .string()
    .min(1, { message: 'Vui lòng nhập đơn giá' })
    .refine((val) => !isNaN(Number(val)) && Number(val) >= 0, {
      message: 'Đơn giá phải là số không âm',
    }),
  batchNumber: z.string().optional(),
  warrantyPeriod: z.string().optional(),
});

export type OutboundOrderItemFormValues = z.infer<typeof outboundOrderItemFormSchema>;
