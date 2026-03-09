import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { User, UserService } from '../../../services/user.service';
import { RouterModule } from '@angular/router';

const usersMock: User[] = [
    {
      userId: "1",
      username: "john_doe",
      name: "John Doe",
      age: 30,
      roles: "1",
      permissions: "1",
      id: "1"
    },
    {
      userId: "2",
      username: "jane_smith",
      name: "Jane Smith",
      age: 25,
      roles: "2",
      permissions: "2",
      id: "2"
    }
  ];

@Component({
  standalone: true,
  selector: 'app-users-list',
  imports: [CommonModule, FormsModule, RouterModule],
    templateUrl: './users-list.component.html',
})

export class UsersListComponent implements OnInit {
  searchTerm: string = "";
  users: User[] = [];

  constructor(private userService: UserService) {}

  get filteredUsers() {
    if (!this.searchTerm) return this.users;
    const term = this.searchTerm.toLowerCase();
    return this.users.filter(u =>
      u.id.toString().includes(term) ||
      u.userId.toLowerCase().includes(term) ||
      u.username.toLowerCase().includes(term) ||
      u.name.toLowerCase().includes(term)
    );
  }

  ngOnInit(): void {
    this.fetchUsers();
  }

  fetchUsers() {
    this.userService.getUsers().subscribe({
      next: (res) => {
        this.users = res;
      },
      error: (err) => {
        console.error(err);
      }
    });
  }


  

  
}
