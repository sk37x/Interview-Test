import {Component, OnInit} from '@angular/core';
import {CommonModule} from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { UserDetail, UserService } from 'src/app/services/user.service';

@Component({
    standalone: true,
    selector: 'app-user-detail',
    imports: [CommonModule, RouterModule],
    templateUrl: './user-detail.component.html',
})
export class UserDetailComponent implements OnInit {
    userId$: string = "";
    userDetail$?: UserDetail; 
    constructor(private route: ActivatedRoute, private userService: UserService) {
    }

    get userId() {
        return this.userId$;
    }
    
    get userDetail() {
        return this.userDetail$ ?? null;
    }
    
    ngOnInit(): void {
        this.userId$ = this.route.snapshot.paramMap.get('id') || "";

        if (this.userId) {
            this.userService.getUserById(this.userId).subscribe({
                next: (res) => {
                    this.userDetail$ = res;
                    console.log(this.userDetail$);
                },
                error: (err) => {
                    console.error(err);
                }
            });
        }

    }
}
