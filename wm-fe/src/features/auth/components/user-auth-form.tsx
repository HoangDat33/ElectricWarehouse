'use client';
import { Button } from '@/components/ui/button';
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage
} from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { zodResolver } from '@hookform/resolvers/zod';
import { useSearchParams } from 'next/navigation';
import { useState, useTransition } from 'react';
import { useForm } from 'react-hook-form';
import { toast } from 'sonner';
import { type LoginFormValues, loginFormSchema } from '@/lib/validations';
import { Eye, EyeOff } from 'lucide-react';
import { login } from '@/services/auth';


export default function UserAuthForm() {
  const searchParams = useSearchParams();
  const [showPassword, setShowPassword] = useState(false);
  const callbackUrl = searchParams.get('callbackUrl');
  const [loading, startTransition] = useTransition();
  const defaultValues = {
    email: '',
    password: ''
  };
  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginFormSchema),
    defaultValues
  });

  const onSubmit = async (data: LoginFormValues) => {
    startTransition(() => {
      console.log('Đăng nhập với dữ liệu:', data);
      toast.success('Signed In Successfully!');
    });

    try {
      const response = await login(data.email, data.password);
      localStorage.setItem('token', response.data.token);
      localStorage.setItem('refresh-token', response.data.refreshToken);
      if (response) {
        toast.success('Đăng nhập thành công!');
        window.location.href = callbackUrl || '/';
      } else {
        toast.error(response || 'Đăng nhập thất bại!');
      }
    } catch (error) {
      console.error('Lỗi đăng nhập:', error);
      toast.error('Đăng nhập thất bại! Vui lòng thử lại sau.');
    }
  };

  return (
    <>
      <Form {...form}>
        <form
          onSubmit={form.handleSubmit(onSubmit)}
          className='w-full space-y-2'
        >
          <FormField
            control={form.control}
            name='email'
            render={({ field }) => (
              <FormItem>
                <FormLabel>Email</FormLabel>
                <FormControl>
                  <Input
                    type='text'
                    placeholder='Nhập email của bạn...'
                    disabled={loading}
                    {...field}
                  />
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />

          <FormField
            control={form.control}
            name='password'
            render={({ field }) => (
              <FormItem>
                <FormLabel>Mật khẩu</FormLabel>
                <FormControl>
                  <div className='relative'>
                    <Input
                      type={showPassword ? 'text' : 'password'}
                      placeholder='Nhập mật khẩu của bạn...'
                      disabled={loading}
                      {...field}
                      className='pr-10'
                    />
                    <button
                      type='button'
                      onClick={() => setShowPassword(!showPassword)}
                      className='absolute right-3 top-1/2 -translate-y-1/2 text-muted-foreground'
                      tabIndex={-1}
                    >
                      {showPassword ? <EyeOff className='w-5 h-5 cursor-pointer' /> : <Eye className='w-5 h-5 cursor-pointer' />}
                    </button>
                  </div>
                </FormControl>
                <FormMessage />
              </FormItem>
            )}
          />

          <Button
            disabled={loading}
            className='mt-2 ml-auto w-full'
            type='submit'
          >
            Đăng nhập
          </Button>
        </form>
      </Form>
    </>
  );
}
