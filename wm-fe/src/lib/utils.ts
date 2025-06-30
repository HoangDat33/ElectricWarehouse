import { type ClassValue, clsx } from 'clsx';
import { twMerge } from 'tailwind-merge';

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

export function formatBytes(
  bytes: number,
  opts: {
    decimals?: number;
    sizeType?: 'accurate' | 'normal';
  } = {}
) {
  const { decimals = 0, sizeType = 'normal' } = opts;

  const sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB'];
  const accurateSizes = ['Bytes', 'KiB', 'MiB', 'GiB', 'TiB'];
  if (bytes === 0) return '0 Byte';
  const i = Math.floor(Math.log(bytes) / Math.log(1024));
  return `${(bytes / Math.pow(1024, i)).toFixed(decimals)} ${
    sizeType === 'accurate'
      ? (accurateSizes[i] ?? 'Bytest')
      : (sizes[i] ?? 'Bytes')
  }`;
}
export function isGuid(id: string) {
  return /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/.test(id);
}


export function buildODataQuery({ page, limit, status, search }: { page: string; limit: string; status?: string; search?: string }) {
  const params: string[] = [];

  // Phân trang
  const skip = (parseInt(page) - 1) * parseInt(limit);
  params.push(`$top=${limit}`);
  params.push(`$skip=${skip}`);

  // Lọc status
  let filter = '';
  if (status) {
    filter += `Status eq ${status}`;
  }

  // Lọc phone hoặc username
  if (search) {
    const searchFilter = `(contains(Phone,'${search}') or contains(Username,'${search}'))`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}
