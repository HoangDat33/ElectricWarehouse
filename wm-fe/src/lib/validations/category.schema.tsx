import { z } from 'zod';
  
export const categoryFormSchema = z.object({
    name: z.string().min(2, {
        message: 'Tên phải có nhiều hơn 2 kí tự.'
    }),
    description: z.string().min(10, {
        message: 'Mô tả phải có nhiều hơn 10 kí tự'
    }),
    parentId: z.string().optional(),
});

export type CategoryFormValues = z.infer<typeof categoryFormSchema>;
