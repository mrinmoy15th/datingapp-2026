import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Inject, inject, Service } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { Member, Photo } from '../../types/member';

@Service()
export class MemberService {
    private http = inject(HttpClient);
    private baseUrl = environment.apiUrl;

    getMembers(){
        return this.http.get<Member[]>(this.baseUrl + 'member/members')
    }

    getMember(id :string){
        return this.http.get<Member>(this.baseUrl + 'member/members/' + id)
    }

    getMemberPhotos(id:string){
        return this.http.get<Photo[]>(this.baseUrl + 'member/members/' + id + '/photos')
    }
    
}
