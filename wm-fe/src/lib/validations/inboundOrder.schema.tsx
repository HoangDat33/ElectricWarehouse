import { z } from 'zod';

export const inboundOrderFormSchema = z.object({
  supplierId: z.string().min(1, { message: 'Vui lòng chọn nhà cung cấp' }),
  code: z.string().min(1, { message: 'Vui lòng nhập mã phiếu nhập' }),
  status: z.number().optional(),
  totalAmount: z.number().optional(),
  expectedDate: z.string().optional(),
  receivedDate: z.string().optional(),
  note: z.string().optional(),
  createdById: z.string().optional(),
  approvedById: z.string().optional(),
});

export type InboundOrderFormValues = z.infer<typeof inboundOrderFormSchema>;
