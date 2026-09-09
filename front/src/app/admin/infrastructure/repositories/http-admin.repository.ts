import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import type {
  AdminRepository,
  ClientListItem,
  CreateClientInput,
  CreateClientResult,
  CreateRoleInput,
  CreateRoleResult,
  CreateUserInput,
  CreateUserResult,
  ListUsersResult,
  PermissionItem,
  ResetUserPasswordInput,
  ResetUserPasswordResult,
  RoleDetail,
  RoleListItem,
  RotateClientSecretResult,
  SetUserRolesResult,
  UpdateClientInput,
  UpdateClientResult,
  UpdateRoleInput,
  UpdateUserInput,
  UpdateUserResult,
  UserDetail,
} from '../../domain/repositories/admin.repository';
import type {
  ClientItemDto,
  CreateClientResponseDto,
  CreateRoleResponseDto,
  CreateUserResponseDto,
  ListClientsResponseDto,
  ListPermissionsResponseDto,
  ListRolesResponseDto,
  ListUsersResponseDto,
  PermissionItemDto,
  ResetUserPasswordResponseDto,
  RoleDetailResponseDto,
  RoleItemDto,
  RotateClientSecretResponseDto,
  SetUserRolesResponseDto,
  UpdateClientResponseDto,
  UpdateUserResponseDto,
  UserDetailResponseDto,
} from '../dtos/admin.dto';
import { ADMIN_API, ADMIN_API_QUERY, ADMIN_API_SEGMENTS } from '../admin-api.constants';
import {
  toClientListItem,
  toCreateClientResult,
  toCreateRoleResult,
  toCreateUserResult,
  toListUsersResult,
  toPermissionItem,
  toResetUserPasswordResult,
  toRoleDetail,
  toRoleListItem,
  toRotateClientSecretResult,
  toSetUserRolesResult,
  toUpdateClientResult,
  toUpdateUserResult,
  toUserDetail,
} from '../mappers/admin.mapper';

interface MessageResponseDto {
  readonly message: string;
}

@Injectable({ providedIn: 'root' })
export class HttpAdminRepository implements AdminRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  // --- Usuários ---

  async listUsers(
    search: string | null,
    roleId: string | null,
    page: number,
    pageSize: number,
  ): Promise<ListUsersResult> {
    let params = new HttpParams()
      .set(ADMIN_API_QUERY.page, page)
      .set(ADMIN_API_QUERY.pageSize, pageSize);
    if (search) params = params.set(ADMIN_API_QUERY.search, search);
    if (roleId) params = params.set(ADMIN_API_QUERY.roleId, roleId);

    const dto = await firstValueFrom(
      this.http.get<ListUsersResponseDto>(this.usersUrl(), { params }),
    );
    return toListUsersResult(dto);
  }

  async getUser(userId: string): Promise<UserDetail> {
    const dto = await firstValueFrom(
      this.http.get<UserDetailResponseDto>(this.usersUrl(userId)),
    );
    return toUserDetail(dto);
  }

  async createUser(input: CreateUserInput): Promise<CreateUserResult> {
    const dto = await firstValueFrom(
      this.http.post<CreateUserResponseDto>(this.usersUrl(), input),
    );
    return toCreateUserResult(dto);
  }

  async updateUser(userId: string, input: UpdateUserInput): Promise<UpdateUserResult> {
    const dto = await firstValueFrom(
      this.http.put<UpdateUserResponseDto>(this.usersUrl(userId), input),
    );
    return toUpdateUserResult(dto);
  }

  async deleteUser(userId: string): Promise<void> {
    await firstValueFrom(this.http.delete<MessageResponseDto>(this.usersUrl(userId)));
  }

  async setUserRoles(userId: string, roleIds: readonly string[]): Promise<SetUserRolesResult> {
    const dto = await firstValueFrom(
      this.http.put<SetUserRolesResponseDto>(
        this.usersUrl(userId, ADMIN_API_SEGMENTS.roles),
        { roleIds },
      ),
    );
    return toSetUserRolesResult(dto);
  }

  async lockUser(userId: string, reason: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(this.usersUrl(userId, ADMIN_API_SEGMENTS.lock), {
        reason,
      }),
    );
  }

  async unlockUser(userId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(this.usersUrl(userId, ADMIN_API_SEGMENTS.unlock), {}),
    );
  }

  async resetUserPassword(
    userId: string,
    input: ResetUserPasswordInput,
  ): Promise<ResetUserPasswordResult> {
    const dto = await firstValueFrom(
      this.http.post<ResetUserPasswordResponseDto>(
        this.usersUrl(userId, ADMIN_API_SEGMENTS.passwordReset),
        input,
      ),
    );
    return toResetUserPasswordResult(dto);
  }

  async resendEmailConfirmation(userId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        this.usersUrl(userId, ADMIN_API_SEGMENTS.resendConfirmation),
        {},
      ),
    );
  }

  async confirmUserEmail(userId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        this.usersUrl(userId, ADMIN_API_SEGMENTS.confirmEmail),
        {},
      ),
    );
  }

  async revokeUserSessions(userId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        this.usersUrl(userId, ADMIN_API_SEGMENTS.revokeSessions),
        {},
      ),
    );
  }

  async disableUserTwoFactor(userId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<MessageResponseDto>(this.usersUrl(userId, ADMIN_API_SEGMENTS.twoFactor)),
    );
  }

  // --- Papéis ---

  async listRoles(): Promise<readonly RoleListItem[]> {
    const dto = await firstValueFrom(
      this.http.get<ListRolesResponseDto>(`${this.baseUrl}${ADMIN_API.roles}`),
    );
    return dto.items.map((item: RoleItemDto) => toRoleListItem(item));
  }

  async getRole(roleId: string): Promise<RoleDetail> {
    const dto = await firstValueFrom(
      this.http.get<RoleDetailResponseDto>(`${this.baseUrl}${ADMIN_API.roles}/${roleId}`),
    );
    return toRoleDetail(dto);
  }

  async createRole(input: CreateRoleInput): Promise<CreateRoleResult> {
    const dto = await firstValueFrom(
      this.http.post<CreateRoleResponseDto>(`${this.baseUrl}${ADMIN_API.roles}`, input),
    );
    return toCreateRoleResult(dto);
  }

  async updateRole(roleId: string, input: UpdateRoleInput): Promise<CreateRoleResult> {
    const dto = await firstValueFrom(
      this.http.put<CreateRoleResponseDto>(`${this.baseUrl}${ADMIN_API.roles}/${roleId}`, input),
    );
    return toCreateRoleResult(dto);
  }

  async deleteRole(roleId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<MessageResponseDto>(`${this.baseUrl}${ADMIN_API.roles}/${roleId}`),
    );
  }

  async assignRole(userId: string, roleId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        this.usersUrl(userId, `${ADMIN_API_SEGMENTS.roles}/${roleId}`),
        {},
      ),
    );
  }

  async removeRole(userId: string, roleId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<MessageResponseDto>(
        this.usersUrl(userId, `${ADMIN_API_SEGMENTS.roles}/${roleId}`),
      ),
    );
  }

  // --- Clients machine-to-machine ---

  async listClients(): Promise<readonly ClientListItem[]> {
    const dto = await firstValueFrom(
      this.http.get<ListClientsResponseDto>(`${this.baseUrl}${ADMIN_API.clients}`),
    );
    return dto.items.map((item: ClientItemDto) => toClientListItem(item));
  }

  async createClient(input: CreateClientInput): Promise<CreateClientResult> {
    const dto = await firstValueFrom(
      this.http.post<CreateClientResponseDto>(`${this.baseUrl}${ADMIN_API.clients}`, input),
    );
    return toCreateClientResult(dto);
  }

  async updateClient(id: string, input: UpdateClientInput): Promise<UpdateClientResult> {
    const dto = await firstValueFrom(
      this.http.put<UpdateClientResponseDto>(`${this.baseUrl}${ADMIN_API.clients}/${id}`, input),
    );
    return toUpdateClientResult(dto);
  }

  async deleteClient(id: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<MessageResponseDto>(`${this.baseUrl}${ADMIN_API.clients}/${id}`),
    );
  }

  async revokeClient(clientId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        `${this.baseUrl}${ADMIN_API.clients}/${clientId}/${ADMIN_API_SEGMENTS.revoke}`,
        {},
      ),
    );
  }

  async reactivateClient(clientId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        `${this.baseUrl}${ADMIN_API.clients}/${clientId}/${ADMIN_API_SEGMENTS.reactivate}`,
        {},
      ),
    );
  }

  async rotateClientSecret(id: string): Promise<RotateClientSecretResult> {
    const dto = await firstValueFrom(
      this.http.post<RotateClientSecretResponseDto>(
        `${this.baseUrl}${ADMIN_API.clients}/${id}/${ADMIN_API_SEGMENTS.rotateSecret}`,
        {},
      ),
    );
    return toRotateClientSecretResult(dto);
  }

  // --- Catálogo de permissões ---

  async listPermissions(): Promise<readonly PermissionItem[]> {
    const dto = await firstValueFrom(
      this.http.get<ListPermissionsResponseDto>(`${this.baseUrl}${ADMIN_API.permissions}`),
    );
    return dto.items.map((item: PermissionItemDto) => toPermissionItem(item));
  }

  private usersUrl(...segments: readonly string[]): string {
    return [`${this.baseUrl}${ADMIN_API.users}`, ...segments].join('/');
  }
}
