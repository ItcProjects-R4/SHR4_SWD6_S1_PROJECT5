// ─── Auth Types ──────────────────────────────────────────────────────────────
export interface AuthResponse {
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  token: string;
  roles: string[];
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber?: string;
  role: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface VerifyEmailRequest {
  email: string;
  otp: string;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface ResetPasswordRequest {
  email: string;
  otp: string;
  newPassword: string;
}

// ─── User Types ───────────────────────────────────────────────────────────────
export type UserRole = "Admin" | "Teacher" | "Student" | "Guardian";

export interface CurrentUser {
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  roles: UserRole[];
}

export interface UserAdminDto {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  isActive: boolean;
  isEmailVerified: boolean;
  roles: string[];
}

// ─── Halaqa Types ──────────────────────────────────────────────────────────────
export enum GenderType {
  Male = 1,
  Female = 2,
  Mixed = 3,
}

export enum HalaqaTeacherRole {
  MainTeacher = 1,
  AssistantTeacher = 2,
  Supervisor = 3,
}

export interface HalaqaTeacherDto {
  teacherId: string;
  teacherName: string;
  role: HalaqaTeacherRole;
  startDate: string;
  endDate?: string;
  isActive: boolean;
}

export interface HalaqaStudentDto {
  studentId: string;
  studentName: string;
  joinDate: string;
  leaveDate?: string;
  isCurrent: boolean;
}

export interface HalaqaDto {
  id: string;
  name: string;
  description?: string;
  genderType: GenderType;
  capacity?: number;
  isActive: boolean;
  teachers: HalaqaTeacherDto[];
  students: HalaqaStudentDto[];
}

export interface CreateHalaqaCommand {
  name: string;
  description?: string;
  genderType: GenderType;
  capacity?: number;
  isActive: boolean;
}

export interface UpdateHalaqaCommand {
  id: string;
  name: string;
  description?: string;
  genderType: GenderType;
  capacity?: number;
  isActive: boolean;
}

export interface AssignTeacherRequest {
  teacherId: string;
  role: HalaqaTeacherRole;
  startDate: string;
}

// ─── Teacher & Guardian DTOs ──────────────────────────────────────────────────
export interface TeacherDto {
  id: string;
  userId?: string;
  firstName: string;
  lastName: string;
  specialization?: string;
  isActive: boolean;
}

export enum RelationshipType {
  Father = 1,
  Mother = 2,
  Brother = 3,
  Sister = 4,
  Uncle = 5,
  Aunt = 6,
  Other = 99,
}

export interface GuardianStudentDto {
  studentId: string;
  studentName: string;
  relationshipType: RelationshipType;
  isPrimary: boolean;
}

export interface GuardianDto {
  id: string;
  userId?: string;
  firstName: string;
  lastName: string;
  dateOfBirth?: string;
  isActive: boolean;
  phoneNumbers: string[];
  students: GuardianStudentDto[];
}

// ─── Student Types ─────────────────────────────────────────────────────────────
export enum Gender {
  Male = 1,
  Female = 2,
}

export interface StudentGuardianDto {
  guardianId: string;
  guardianName: string;
  relationshipType: RelationshipType;
  isPrimary: boolean;
  phoneNumbers: string[];
}

export interface StudentHalaqaDto {
  halaqaId: string;
  halaqaName: string;
  joinDate: string;
  leaveDate?: string;
  isCurrent: boolean;
}

export interface StudentDto {
  id: string;
  userId?: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: Gender;
  level: number;
  enrollmentDate: string;
  isActive: boolean;
  guardians: StudentGuardianDto[];
  halaqas: StudentHalaqaDto[];
}

export interface CreateStudentCommand {
  userId?: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: Gender;
  level: number;
  enrollmentDate: string;
}

export interface UpdateStudentCommand {
  id: string;
  userId?: string;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  gender: Gender;
  level: number;
  enrollmentDate: string;
  isActive: boolean;
}

export interface AssignStudentHalaqaRequest {
  halaqaId: string;
  joinDate: string;
}

// ─── Daily Operations Types ────────────────────────────────────────────────────
export enum AttendanceStatus {
  Present = 1,
  Absent = 2,
  Late = 3,
  Excused = 4,
}

export interface StudentAttendanceInput {
  studentId: string;
  status: AttendanceStatus;
  notes?: string;
}

export interface RecordAttendanceCommand {
  halaqaId: string;
  attendanceDate: string;
  recordedByTeacherId: string;
  students: StudentAttendanceInput[];
}

export interface AttendanceDto {
  id: string;
  studentId: string;
  studentName: string;
  halaqaId: string;
  halaqaName: string;
  attendanceDate: string;
  status: AttendanceStatus;
  recordedByTeacherId: string;
  recordedByTeacherName?: string;
  notes?: string;
  createdAt: string;
}

export enum RecitationType {
  NewMemorization = 1,
  Revision = 2,
  Test = 3,
  Correction = 4,
}

export interface RecordRecitationCommand {
  studentId: string;
  teacherId: string;
  startingSurahId: string;
  endingSurahId: string;
  halaqaId?: string | null;
  recitationDate: string;
  type: RecitationType;
  startingAyah: number;
  endingAyah: number;
  grade: number;
  notes?: string;
}

export interface RecitationDto {
  id: string;
  studentId: string;
  studentName: string;
  teacherId: string;
  teacherName: string;
  surahId: string;
  surahNumber: number;
  surahNameArabic: string;
  surahNameEnglish: string;
  endingSurahId: string;
  endingSurahNumber: number;
  endingSurahNameArabic: string;
  endingSurahNameEnglish: string;
  halaqaId?: string;
  halaqaName?: string;
  recitationDate: string;
  type: RecitationType;
  startingAyah: number;
  endingAyah: number;
  grade: number;
  notes?: string;
  createdAt: string;
}

export enum PreparationStatus {
  Assigned = 1,
  Prepared = 2,
  NotPrepared = 3,
  Reviewed = 4,
}

export enum PreparationType {
  NewMemorization = 1,
  Revision = 2,
  Reading = 3,
}

export interface RecordPreparationCommand {
  studentId: string;
  surahId: string;
  startingAyah: number;
  endingAyah: number;
  type: PreparationType;
  status: PreparationStatus;
  notes?: string;
}

export interface PreparationDto {
  id: string;
  studentId: string;
  studentName: string;
  surahId: string;
  surahNumber: number;
  surahNameArabic: string;
  startingAyah: number;
  endingAyah: number;
  type: PreparationType;
  status: PreparationStatus;
  notes?: string;
  createdAt: string;
}

// ─── Surah Types ───────────────────────────────────────────────────────────────
export enum RevelationType {
  Makki = 1,
  Madani = 2,
}

export interface Surah {
  id: string;
  number: number;
  nameArabic: string;
  nameEnglish?: string;
  ayahCount: number;
  revelationType: RevelationType;
}

// ─── Achievements Types ────────────────────────────────────────────────────────
export enum AchievementType {
  SurahCompletion = 0,
  JuzCompletion = 1,
  FullQuranCompletion = 2,
  ActivityExcellence = 3,
  AttendanceExcellence = 4,
  RecitationExcellence = 5,
  CommitteeLeadership = 6,
  Other = 7,
}

export interface StudentAchievementDto {
  id: string;
  studentId: string;
  studentName: string;
  achievementType: AchievementType;
  description: string;
  dateAwarded: string;
  notes?: string;
}

export interface CreateAchievementCommand {
  studentId: string;
  achievementType: AchievementType;
  description: string;
  dateAwarded: string;
  notes?: string;
}

export interface UpdateAchievementCommand {
  id: string;
  studentId: string;
  achievementType: AchievementType;
  description: string;
  dateAwarded: string;
  notes?: string;
}

// ─── Notifications Types ───────────────────────────────────────────────────────
export enum NotificationType {
  General = 0,
  AbsenceAlert = 1,
  RecitationExcellent = 2,
  ActivityInvitation = 3,
  AchievementAwarded = 4,
  CommitteeMembership = 5,
  Reminder = 6,
}

export interface NotificationDto {
  id: string;
  userId: string;
  title: string;
  message: string;
  type: NotificationType;
  isRead: boolean;
  createdAt: string;
}

export interface SendNotificationCommand {
  userId: string;
  title: string;
  message: string;
  type: NotificationType;
}

// ─── Profile Types ────────────────────────────────────────────────────────────
export interface StudentHalaqaDetailDto {
  halaqaId: string;
  halaqaName: string;
  description?: string;
  joinDate: string;
  leaveDate?: string;
  isCurrent: boolean;
  teachers: string[];
}

export interface StudentAttendanceDetailDto {
  id: string;
  attendanceDate: string;
  status: string;
  notes?: string;
  recordedByTeacherName?: string;
}

export interface StudentRecitationDetailDto {
  id: string;
  surahName: string;
  startingAyah: number;
  endingAyah: number;
  type: string;
  grade: number;
  notes?: string;
  recitationDate: string;
  teacherName: string;
}

export interface StudentAchievementDetailDto {
  id: string;
  title: string;
  achievementType: string;
  description?: string;
  achievementDate: string;
}

export interface StudentProfileDto {
  studentId: string;
  level: number;
  enrollmentDate: string;
  isActive: boolean;
  halaqas: StudentHalaqaDetailDto[];
  attendances: StudentAttendanceDetailDto[];
  recitations: StudentRecitationDetailDto[];
  achievements: StudentAchievementDetailDto[];
}

export interface TeacherHalaqaDetailDto {
  halaqaId: string;
  name: string;
  description?: string;
  studentCount: number;
  role: string;
  isActive: boolean;
}

export interface TeacherProfileDto {
  teacherId: string;
  scientificLevel: string;
  halaqas: TeacherHalaqaDetailDto[];
}

export interface ChildProfileDto {
  studentId: string;
  firstName: string;
  lastName: string;
  relationshipType: string;
  profile: StudentProfileDto;
}

export interface GuardianProfileDto {
  guardianId: string;
  children: ChildProfileDto[];
}

export interface UserProfileDto {
  userId: string;
  firstName: string;
  lastName: string;
  email: string;
  roles: string[];
  studentProfile?: StudentProfileDto;
  teacherProfile?: TeacherProfileDto;
  guardianProfile?: GuardianProfileDto;
}
