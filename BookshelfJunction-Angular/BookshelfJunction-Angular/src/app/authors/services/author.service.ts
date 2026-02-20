import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { Author, CreateAuthorRequest } from '../models/author.model';

@Injectable({ providedIn: 'root' })
export class AuthorService {
  private readonly apiUrl = `${environment.apiUrl}/authors`;

  private _authors$ = new BehaviorSubject<Author[]>([]);
  readonly authors$ = this._authors$.asObservable();

  constructor(private http: HttpClient) {}

  getAll(): Observable<Author[]> {
    return this.http.get<Author[]>(this.apiUrl).pipe(
      tap(authors => this._authors$.next(authors))
    );
  }

  create(request: CreateAuthorRequest): Observable<Author> {
    return this.http.post<Author>(this.apiUrl, request);
  }
}
