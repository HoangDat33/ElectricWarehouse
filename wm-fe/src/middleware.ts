import { NextResponse } from 'next/server';
import type { NextRequest } from 'next/server';

export function middleware(request: NextRequest) {
  const token = request.cookies.get('token')?.value;
  const isAuthPage = request.nextUrl.pathname.startsWith('/auth');

  // Nếu đang ở trang auth và đã có token, chuyển về dashboard
  // if (isAuthPage && token) {
  //   return NextResponse.redirect(new URL('/dashboard', request.url));
  // }

  // // Nếu không phải trang auth và chưa có token, chuyển về trang login
  // if (!isAuthPage && !token) {
  //   return NextResponse.redirect(new URL('/auth/sign-in', request.url));
  // }

  return NextResponse.next();
}

// Chỉ áp dụng middleware cho các route cần bảo vệ
export const config = {
  matcher: [
    /*
     * Match all request paths except for the ones starting with:
     * - api (API routes)
     * - _next/static (static files)
     * - _next/image (image optimization files)
     * - favicon.ico (favicon file)
     * - public folder
     */
    '/((?!api|_next/static|_next/image|favicon.ico|public).*)',
  ],
}; 