import { Component, OnInit } from '@angular/core';
import { BookService } from '../../../books/services/book.service';
import { AuthorService } from '../../../authors/services/author.service';
import { AuthService } from '../../../auth/services/auth.service';
import { Observable, combineLatest } from 'rxjs';
import { map } from 'rxjs/operators';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  totalBooks$ = this.bookService.books$.pipe(map(b => b.length));
  totalAuthors$ = this.authorService.authors$.pipe(map(a => a.length));
  currentUser$ = this.authService.currentUser$;

  avgPrice$ = this.bookService.books$.pipe(
    map(books => books.length
      ? books.reduce((sum, b) => sum + b.price, 0) / books.length
      : 0)
  );

  constructor(
    private bookService: BookService,
    private authorService: AuthorService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.bookService.getAll().subscribe();
    this.authorService.getAll().subscribe();
  }

  onLogout(): void {
    this.authService.logout();
  }
}
