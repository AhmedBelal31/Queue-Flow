export interface DashboardSummary {
  fromDate: string;
  toDate: string;
  tickets: {
    total: number;
    waiting: number;
    called: number;
    inProgress: number;
    completed: number;
    cancelled: number;
    noShow: number;
    expired: number;
    noShowRatePercent: number;
  };
  appointments: {
    total: number;
    pending: number;
    confirmed: number;
    inProgress: number;
    completed: number;
    cancelled: number;
    noShow: number;
    totalRevenue: number;
  };
  employeePerformance: {
    employeeId: string;
    fullName: string;
    ticketsCompleted: number;
    appointmentsCompleted: number;
    revenueGenerated: number;
  }[];
  topServices: {
    serviceId: string;
    serviceName: string;
    totalTickets: number;
    totalAppointments: number;
    revenueGenerated: number;
  }[];
}

export interface ProviderItem {
  id: string;
  name: string;
  description: string;
  phoneNumber: string;
  address: string;
  createdAt: string;
}

export interface ServiceItem {
  id: string;
  providerId: string;
  name: string;
  description: string;
  price: number;
  durationInMinutes: number;
  isActive: boolean;
}

export interface EmployeeItem {
  id: string;
  providerId: string;
  userId: string | null;
  fullName: string;
  jobTitle: string;
  email: string | null;
  isActive: boolean;
}

export interface WorkingHourItem {
  id?: string;
  dayOfWeek: number;
  dayName: string;
  openTime: string;
  closeTime: string;
  isClosed: boolean;
}

export interface HolidayItem {
  id: string;
  providerId: string;
  date: string;
  reason: string;
}

export interface QueueItem {
  id: string;
  providerId: string;
  serviceId: string;
  serviceName: string;
  name: string;
  queueDate: string;
  status: string;
  maxCapacity: number | null;
  currentTicketNumber: number;
  waitingCount?: number;
  createdAt: string;
}

export interface TicketItem {
  id: string;
  queueId: string;
  queueName: string;
  customerId: string;
  servedByEmployeeId: string | null;
  ticketNumber: number;
  status: string;
  peopleAhead: number;
  estimatedWaitMinutes: number;
  createdAt: string;
  calledAt: string | null;
  completedAt: string | null;
}

export interface AppointmentItem {
  id: string;
  customerId: string;
  customerName: string;
  serviceId: string;
  serviceName: string;
  providerId: string;
  servedByEmployeeId: string | null;
  employeeName: string | null;
  appointmentDate: string;
  endDate: string;
  priceAtBooking: number;
  status: string;
  holdExpiresAt: string | null;
  createdAt: string;
}

export interface AvailableSlot {
  startTime: string;
  endTime: string;
}
