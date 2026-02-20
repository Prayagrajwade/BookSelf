import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, timer } from 'rxjs';
import { switchMap, tap } from 'rxjs/operators';
import { environment } from '../../../environments/environment';
import { Book, BookPriceHistory, CreateBookRequest } from '../models/book.model';

@Injectable({ providedIn: 'root' })
export class BookService {
  private readonly apiUrl = `${environment.apiUrl}/books`;

  private _books$ = new BehaviorSubject<Book[]>([]);
  readonly books$ = this._books$.asObservable();

  private _selectedBook$ = new BehaviorSubject<Book | null>(null);
  readonly selectedBook$ = this._selectedBook$.asObservable();

  constructor(private http: HttpClient) {}

  startLivePolling(): Observable<Book[]> {
    return timer(0, 5000).pipe(
      switchMap(() => this.http.get<Book[]>(this.apiUrl)),
      tap(books => this._books$.next(books))
    );
  }

  getAll(): Observable<Book[]> {
    return this.http.get<Book[]>(this.apiUrl).pipe(
      tap(books => this._books$.next(books))
    );
  }

  getById(id: string): Observable<Book> {
    return this.http.get<Book>(`${this.apiUrl}/${id}`).pipe(
      tap(book => this._selectedBook$.next(book))
    );
  }

  getPriceHistory(bookId: string, take = 50): Observable<BookPriceHistory[]> {
    return this.http.get<BookPriceHistory[]>(
      `${this.apiUrl}/${bookId}/price-history?take=${take}`
    );
  }

  create(request: CreateBookRequest): Observable<Book> {
    return this.http.post<Book>(this.apiUrl, request);
  }

  update(id: string, request: Partial<Book>): Observable<Book> {
    return this.http.put<Book>(`${this.apiUrl}/${id}`, { id, ...request });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  setSelectedBook(book: Book | null): void {
    this._selectedBook$.next(book);
  }
}
