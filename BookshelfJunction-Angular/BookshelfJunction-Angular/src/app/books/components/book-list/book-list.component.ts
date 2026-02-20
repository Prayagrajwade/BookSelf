import { Component, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { BookService } from '../../services/book.service';
import { Book } from '../../models/book.model';

@Component({
  selector: 'app-book-list',
  templateUrl: './book-list.component.html',
  styleUrls: ['./book-list.component.scss']
})
export class BookListComponent implements OnInit, OnDestroy {
  books: Book[] = [];
  isLoading = true;
  errorMessage = '';
  private pollSubscription?: Subscription;

  constructor(private bookService: BookService, private router: Router) {}

  ngOnInit(): void {
    this.pollSubscription = this.bookService.startLivePolling().subscribe({
      next: (books) => {
        this.books = books;
        this.isLoading = false;
      },
      error: (err) => {
        this.errorMessage = 'Failed to load books. Retrying...';
        this.isLoading = false;
      }
    });
  }

  ngOnDestroy(): void {
    this.pollSubscription?.unsubscribe();
  }

  onViewDetail(book: Book): void {
    this.bookService.setSelectedBook(book);
    this.router.navigate(['/books', book.id]);
  }

  trackByBookId(_: number, book: Book): string {
    return book.id;
  }
}
