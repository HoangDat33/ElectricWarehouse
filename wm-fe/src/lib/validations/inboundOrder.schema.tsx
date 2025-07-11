import { z } from 'zod';

export const inboundOrderFormSchema = z.object({
  supplierId: z.string().min(1, { message: 'Vui lòng chọn nhà cung cấp' }),
  code: z.string().min(1, { message: 'Vui lòng nhập mã phiếu nhập' }),
  status: z.number().optional(),
  totalAmount: z.string().optional(),
  expectedDate: z.string().optional(),
  receivedDate: z.string().optional(),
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

export type InboundOrderFormValues = z.infer<typeof inboundOrderFormSchema>;


export const inboundOrderItemFormSchema = z.object({
  inboundOrderId: z.string().optional(),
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
  warrantyPeriod: z
    .string()
    .refine((val) => !val || (!isNaN(Number(val)) && Number(val) >= 0), {
      message: 'Thời hạn bảo hành phải là số không âm',
    })
    .optional(),
});

export type InboundOrderItemFormValues = z.infer<typeof inboundOrderItemFormSchema>;