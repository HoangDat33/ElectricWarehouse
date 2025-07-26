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

  // Search by zone name
  if (search) {
    const searchFilter = `contains(Name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}

export function buildODataInboundOrdersQuery({ page, limit, status, search, totalAmount }: { page: string; limit: string; status?: string; search?: string; totalAmount?: string }) {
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
    const searchFilter = `contains(supplier/name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

    // Lọc theo TotalAmount nhỏ hơn giá trị truyền vào
    if (totalAmount) {
      const amountFilter = `TotalAmount lt ${totalAmount}`;
      filter += filter ? ` and ${amountFilter}` : amountFilter;
    }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}

export function buildODataInboundOrderItemsQuery({ page, limit, status, search, inboundOrderId }: { page: string; limit: string; status?: string; search?: string; inboundOrderId: string }) {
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

  // Lọc theo search
  if (search) {
    const searchFilter = `contains(Product/Name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  // Luôn filter theo inboundOrderId
  if (inboundOrderId) {
    const idFilter = `InboundOrderId eq ${inboundOrderId}`; // Bỏ dấu nháy đơn
    filter += filter ? ` and ${idFilter}` : idFilter;
  }
  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}

export function buildODataOutboundOrdersQuery({ page, limit, status, search, totalAmount }: { page: string; limit: string; status?: string; search?: string; totalAmount?: string }) {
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
    const searchFilter = `contains(customer/name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

    // Lọc theo TotalAmount nhỏ hơn giá trị truyền vào
    if (totalAmount) {
      const amountFilter = `TotalAmount lt ${totalAmount}`;
      filter += filter ? ` and ${amountFilter}` : amountFilter;
    }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}

export function buildODataOutboundOrderItemsQuery({ page, limit, status, search, outboundOrderId }: { page: string; limit: string; status?: string; search?: string; outboundOrderId: string }) {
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

  // Lọc theo search
  if (search) {
    const searchFilter = `contains(supplier/name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  // Luôn filter theo inboundOrderId
  if (outboundOrderId) {
    const idFilter = `OutboundOrderId eq ${outboundOrderId}`; // Bỏ dấu nháy đơn
    filter += filter ? ` and ${idFilter}` : idFilter;
  }
  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}


export function buildODataCustomersQuery({ page, limit, status, search }: { page: string; limit: string; status?: string; search?: string }) {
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

  if (search) {
    const searchFilter = `contains(Name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}

export function buildODataSuppliersQuery({ page, limit, status, search }: { page: string; limit: string; status?: string; search?: string }) {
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

  if (search) {
    const searchFilter = `contains(Name,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}


export function buildODataProductsQuery({
  page,
  limit,
  status,
  search
}: {
  page: string;
  limit: string;
  status?: string;
  search?: string;
}) {
  const params: string[] = [];

  // Phân trang
  const skip = (parseInt(page) - 1) * parseInt(limit);
  params.push(`$top=${limit}`);
  params.push(`$skip=${skip}`);

  // Lọc dữ liệu
  let filter = '';

  if (status) {
    filter += `Status eq ${status}`;
  }

  if (search) {
    const safeSearch = search.replace(/'/g, "''"); // Escape dấu '
    const searchFilter = `(contains(Name,'${safeSearch}') or contains(SerialNumber,'${safeSearch}'))`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }
  

  if (filter) {
    params.push(`$filter=${filter}`); // đừng encode toàn bộ filter
  }

  return params.join('&');
}

export function buildODataCategoriesQuery({
  page,
  limit,
  status,
  search
}: {
  page: string;
  limit: string;
  status?: string;
  search?: string;
}) {
  const params: string[] = [];

  const skip = (parseInt(page) - 1) * parseInt(limit);
  params.push(`$top=${limit}`, `$skip=${skip}`);

  const filters: string[] = [];

  if (status) {
    filters.push(`Status eq ${status}`);
  }

  if (search) {
    const safeSearch = search.replace(/'/g, "''");
    filters.push(`(contains(Name,'${safeSearch}'))`);
  }

  if (filters.length) {
    params.push(`$filter=${filters.join(' and ')}`);
  }

  return params.join('&');
}

export function buildODataInternalTransferQuery({ page, limit, status, search }: { page: string; limit: string; status?: string; search?: string; }) {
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

  // Lọc theo code
  if (search) {
    const searchFilter = `contains(code,'${search}')`;
    filter += filter ? ` and ${searchFilter}` : searchFilter;
  }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  // Thêm sắp xếp nếu cần
  // params.push(`$orderby=CreatedAt desc`);

  return params.join('&');
}

export function buildODataInternalTransferItemQuery({ page, limit, status, search, internalTransferId }: { page: string; limit: string; status?: string; search?: string; internalTransferId: string }) {
  const params: string[] = [];

  // Phân trang
  const skip = (parseInt(page) - 1) * parseInt(limit);
  params.push(`$top=${limit}`);
  params.push(`$skip=${skip}`);

  // Lọc theo internalTransferId
  let filter = `InternalTransferId eq ${internalTransferId}`;

  // Lọc status
  if (status) {
    filter += ` and Status eq ${status}`;
  }

  // Lọc theo product serial number
  if (search) {
    const searchFilter = `contains(productSerialNumber,'${search}')`;
    filter += ` and ${searchFilter}`;
  }

  if (filter) {
    params.push(`$filter=${encodeURIComponent(filter)}`);
  }

  return params.join('&');
}