import { NavItem } from '@/types';

export type Product = {
  photo_url: string;
  name: string;
  description: string;
  created_at: string;
  price: number;
  id: number;
  category: string;
  updated_at: string;
};

//Info: The following data is used for the sidebar navigation and Cmd K bar.
export const navItems: NavItem[] = [
  {
    title: 'Trang tổng quan',
    url: '/dashboard/overview',
    icon: 'overview',
    isActive: false,
    shortcut: ['d', 'd'],
    items: []
  },
  {
    title: 'Sản phẩm',
    url: '/dashboard/product',
    icon: 'product',
    shortcut: ['p', 'p'],
    isActive: false,
    items: []
  },
  {
    title: 'Danh mục sản phẩm',
    url: '/dashboard/category',
    icon: 'productCategory',
    shortcut: ['c', 'c'],
    isActive: false,
    items: []
  },
  {
    title: 'Người dùng',
    url: '/dashboard/user',
    icon: 'user',
    shortcut: ['u', 'u'],
    isActive: false,
    items: []
  },
  {
    title: 'Khách hàng',
    url: '/dashboard/customer',
    icon: 'customer',
    shortcut: ['k', 'k'],
    isActive: false,
    items: []
  },
  {
    title: 'Nhà cung cấp',
    url: '/dashboard/supplier',
    icon: 'supplier',
    shortcut: ['n', 'n'],
    isActive: false,
    items: []
  },
  {
    title: 'Nhập hàng',
    url: '/dashboard/inbound-order',
    icon: 'import',
    shortcut: ['i', 'i'],
    isActive: false,
    items: []
  },
  {
    title: 'Xuất hàng',
    url: '/dashboard/outbound-order',
    icon: 'export',
    shortcut: ['x', 'x'],
    isActive: false,
    items: []
  },
  {
    title: 'Chuyển nội bộ',
    url: '/dashboard/internal-transfer',
    icon: 'transfer',
    shortcut: ['t', 't'],
    isActive: false,
    items: []
  },
  {
    title: 'Vùng chứa hàng',
    url: '/dashboard/zone',
    icon: 'warehouse',
    shortcut: ['v', 'v'],
    isActive: false,
    items: []
  },
  {
    title: 'Phân vùng quản lí',
    url: '/dashboard/region',
    icon: 'region',
    shortcut: ['q', 'q'],
    isActive: false,
    items: []
  },
  {
    title: 'Tài khoản',
    url: '#',
    icon: 'account',
    isActive: true,
    items: [
      {
        title: 'Thông tin cá nhân',
        url: '/dashboard/profile',
        icon: 'userPen',
        shortcut: ['m', 'm']
      },
      {
        title: 'Đăng nhập',
        shortcut: ['l', 'l'],
        url: '/',
        icon: 'login'
      }
    ]
  },
];

export interface SaleUser {
  id: number;
  name: string;
  email: string;
  amount: string;
  image: string;
  initials: string;
}

export const recentSalesData: SaleUser[] = [
  {
    id: 1,
    name: 'Olivia Martin',
    email: 'olivia.martin@email.com',
    amount: '+$1,999.00',
    image: 'https://api.slingacademy.com/public/sample-users/1.png',
    initials: 'OM'
  },
  {
    id: 2,
    name: 'Jackson Lee',
    email: 'jackson.lee@email.com',
    amount: '+$39.00',
    image: 'https://api.slingacademy.com/public/sample-users/2.png',
    initials: 'JL'
  },
  {
    id: 3,
    name: 'Isabella Nguyen',
    email: 'isabella.nguyen@email.com',
    amount: '+$299.00',
    image: 'https://api.slingacademy.com/public/sample-users/3.png',
    initials: 'IN'
  },
  {
    id: 4,
    name: 'William Kim',
    email: 'will@email.com',
    amount: '+$99.00',
    image: 'https://api.slingacademy.com/public/sample-users/4.png',
    initials: 'WK'
  },
  {
    id: 5,
    name: 'Sofia Davis',
    email: 'sofia.davis@email.com',
    amount: '+$39.00',
    image: 'https://api.slingacademy.com/public/sample-users/5.png',
    initials: 'SD'
  }
];
