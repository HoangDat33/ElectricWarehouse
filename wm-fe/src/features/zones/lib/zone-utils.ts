// Format zone status to display text
export const formatZoneStatus = (status: number): string => {
  switch (status) {
    case 0:
      return 'Hoạt động';
    case 1:
      return 'Không hoạt động';
    default:
      return 'Không xác định';
  }
};

// Return color class based on zone status
export const getZoneStatusColor = (status: number): string => {
  switch (status) {
    case 0:
      return 'text-green-600 bg-green-50 border-green-100';
    case 1:
      return 'text-red-600 bg-red-50 border-red-100';
    default:
      return 'text-gray-600 bg-gray-50 border-gray-100';
  }
};
