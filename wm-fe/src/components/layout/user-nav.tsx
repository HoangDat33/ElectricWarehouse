'use client';
import { Button } from '@/components/ui/button';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuGroup,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger
} from '@/components/ui/dropdown-menu';
import { UserAvatarProfile } from '@/components/user-avatar-profile';
import { loadUserSuccess } from '@/redux/reducers/user';
import { RootState } from '@/redux/store';
import { useRouter } from 'next/navigation';
import { useEffect } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { toast } from 'sonner';
export function UserNav() {
  const router = useRouter();
  const dispatch = useDispatch();
  const { user } = useSelector((state: RootState) => state.user);
  
  useEffect(() => {
    const storedUser = localStorage.getItem('user');
    if (storedUser) {
      try {
        const parsedUser = JSON.parse(storedUser);
        dispatch(loadUserSuccess(parsedUser));
      } catch (error) {
        console.error('Error parsing stored user:', error);
        router.push('/auth/sign-in');
      }
    } else {
      router.push('/auth/sign-in');
    }
  }, [dispatch, router]);
  
  const handleLogout = () => {
    localStorage.removeItem('user');
    // Xóa cookies
    document.cookie = 'token=; path=/; expires=Thu, 01 Jan 1970 00:00:01 GMT;';
    document.cookie = 'refresh-token=; path=/; expires=Thu, 01 Jan 1970 00:00:01 GMT;';
    
    dispatch(loadUserSuccess({
      id: '',
      username: '',
      fullName: '',
      roleName: '',
      status: 0,
      zone: {
        id: '',
        name: '',
        description: '',
        capacity: 0,
        status: 0
      },
      createdAt: '',
      updatedAt: '',
      deletedAt: '',
      email: '',
      phone: ''
    }));
    toast.success("Đăng xuất thành công");
    router.push("/auth/sign-in");
  }
  
  if (!user) return null;
  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant='ghost' className='relative h-8 w-8 rounded-full'>
          <UserAvatarProfile
            user={{
              id: user.id ?? '',
              username: user.username ?? user.email ?? '',
              fullName: user.fullName ?? '',
              roleName: user.roleName ?? '',
              status: user.status ?? '',
              zone: user.zone ?? '',
              createdAt: user.createdAt ?? '',
              updatedAt: user.updatedAt ?? '',
              deletedAt: user.deletedAt ?? '',
              email: user.email ?? '',
              phone: user.phone ?? ''
            }}
          />
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent
        className='w-56'
        align='end'
        sideOffset={10}
        forceMount
      >
        <DropdownMenuLabel className='font-normal'>
          <div className='flex flex-col space-y-1'>
            <p className='text-sm leading-none font-medium'>
              {user.username}
            </p>
            <p className='text-muted-foreground text-xs leading-none'>
              {user.email}
            </p>
          </div>
        </DropdownMenuLabel>
        <DropdownMenuSeparator />
        <DropdownMenuSeparator />
        <DropdownMenuItem onClick={handleLogout}>
          Đăng xuất
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
