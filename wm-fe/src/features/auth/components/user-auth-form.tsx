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
import { loadUserFail, loadUserRequest, loadUserSuccess } from '@/redux/reducers/user';
import { useDispatch } from 'react-redux';

export default function UserAuthForm() {
  const searchParams = useSearchParams();
  const [showPassword, setShowPassword] = useState(false);
  const callbackUrl = searchParams.get('callbackUrl');
  const [loading, startTransition] = useTransition();
  const [isSubmitting, setIsSubmitting] = useState(false);
  const dispatch = useDispatch();
  const defaultValues = {
    email: '',
    password: ''
  };
  const form = useForm<LoginFormValues>({
    resolver: zodResolver(loginFormSchema),
    defaultValues
  });

  const onSubmit = async (data: LoginFormValues) => {
    try {
      const res = await login(data.email, data.password);
      const userData = res.data;
      // Build a complete User object for your app
      const user = {
        id: userData.id ?? '',
        username: userData.username ?? userData.email ?? '',
        fullName: userData.fullName ?? `${userData.firstName ?? ''} ${userData.lastName ?? ''}`.trim(),
        roleName: userData.roleName ?? userData.role ?? '',
        status: userData.status ?? 0,
        zone: userData.zone ?? {
          id: '',
          name: '',
          description: '',
          capacity: 0,
          status: 0
        },
        createdAt: userData.createdAt ?? '',
        updatedAt: userData.updatedAt ?? '',
        deletedAt: userData.deletedAt ?? '',
        email: userData.email ?? '',
        phone: userData.phone ?? '',
      };

      // Lưu token vào cookie
      document.cookie = `token=${userData.access_token}; path=/`;
      document.cookie = `refresh-token=${userData.refresh_token}; path=/`;
      localStorage.setItem('user', JSON.stringify(user));
      dispatch(loadUserSuccess(user));
      toast.success('Đăng nhập thành công!');
      window.location.href = callbackUrl || '/dashboard';
    } catch (error) {
      dispatch(loadUserFail('Đăng nhập thất bại!'));
      toast.error('Đăng nhập thất bại! Vui lòng thử lại sau.');
    } finally {
      setIsSubmitting(false);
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
