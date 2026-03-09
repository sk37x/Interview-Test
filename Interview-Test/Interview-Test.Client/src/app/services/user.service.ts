import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface User {
  userId: string, 
  username: string,
  name: string,
  age?: number,
  roles: string,
  permissions: string,
  id: string
}

export interface UserDetail {
  id: string
  userId: string, 
  username: string,
  name: string,
  age?: number,
  roles: Role[],
  permissions: string[],
}

export interface Role {
  roleId: number,
  roleName: string
}



@Injectable({ providedIn: 'root' })
export class UserService {
  private api = "https://localhost:44375/gateway/api";
  private apiUser = `${this.api}/user`;
  constructor(private http: HttpClient) {}

  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiUser}/GetUsers`);
  }

  getUserById(id: string): Observable<UserDetail> {
    return this.http.get<UserDetail>(`${this.apiUser}/GetUserById/${id}`);
  }
}
