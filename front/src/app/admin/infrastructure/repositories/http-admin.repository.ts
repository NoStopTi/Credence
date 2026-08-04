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
  ListUsersResult,
  PermissionItem,
  RoleListItem,
} from '../../domain/repositories/admin.repository';
import type {
  ClientItemDto,
  CreateClientResponseDto,
  CreateRoleResponseDto,
  ListClientsResponseDto,
  ListPermissionsResponseDto,
  ListRolesResponseDto,
  ListUsersResponseDto,
  PermissionItemDto,
  RoleItemDto,
} from '../dtos/admin.dto';
import {
  toClientListItem,
  toCreateClientResult,
  toCreateRoleResult,
  toListUsersResult,
  toPermissionItem,
  toRoleListItem,
} from '../mappers/admin.mapper';

interface MessageResponseDto {
  readonly message: string;
}

@Injectable({ providedIn: 'root' })
export class HttpAdminRepository implements AdminRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL);

  async listUsers(search: string | null, page: number, pageSize: number): Promise<ListUsersResult> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search) params = params.set('search', search);

    const dto = await firstValueFrom(
      this.http.get<ListUsersResponseDto>(`${this.baseUrl}/v1/admin/users`, { params }),
    );
    return toListUsersResult(dto);
  }

  async lockUser(userId: string, reason: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/admin/users/${userId}/lock`, {
        reason,
      }),
    );
  }

  async unlockUser(userId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/admin/users/${userId}/unlock`, {}),
    );
  }

  async listRoles(): Promise<readonly RoleListItem[]> {
    const dto = await firstValueFrom(
      this.http.get<ListRolesResponseDto>(`${this.baseUrl}/v1/admin/roles`),
    );
    return dto.items.map((item: RoleItemDto) => toRoleListItem(item));
  }

  async createRole(input: CreateRoleInput): Promise<CreateRoleResult> {
    const dto = await firstValueFrom(
      this.http.post<CreateRoleResponseDto>(`${this.baseUrl}/v1/admin/roles`, input),
    );
    return toCreateRoleResult(dto);
  }

  async assignRole(userId: string, roleId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        `${this.baseUrl}/v1/admin/users/${userId}/roles/${roleId}`,
        {},
      ),
    );
  }

  async removeRole(userId: string, roleId: string): Promise<void> {
    await firstValueFrom(
      this.http.delete<MessageResponseDto>(
        `${this.baseUrl}/v1/admin/users/${userId}/roles/${roleId}`,
      ),
    );
  }

  async listClients(): Promise<readonly ClientListItem[]> {
    const dto = await firstValueFrom(
      this.http.get<ListClientsResponseDto>(`${this.baseUrl}/v1/admin/clients`),
    );
    return dto.items.map((item: ClientItemDto) => toClientListItem(item));
  }

  async createClient(input: CreateClientInput): Promise<CreateClientResult> {
    const dto = await firstValueFrom(
      this.http.post<CreateClientResponseDto>(`${this.baseUrl}/v1/admin/clients`, input),
    );
    return toCreateClientResult(dto);
  }

  async revokeClient(clientId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(`${this.baseUrl}/v1/admin/clients/${clientId}/revoke`, {}),
    );
  }

  async reactivateClient(clientId: string): Promise<void> {
    await firstValueFrom(
      this.http.post<MessageResponseDto>(
        `${this.baseUrl}/v1/admin/clients/${clientId}/reactivate`,
        {},
      ),
    );
  }

  async listPermissions(): Promise<readonly PermissionItem[]> {
    const dto = await firstValueFrom(
      this.http.get<ListPermissionsResponseDto>(`${this.baseUrl}/v1/admin/permissions`),
    );
    return dto.items.map((item: PermissionItemDto) => toPermissionItem(item));
  }
}
