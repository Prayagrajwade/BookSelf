import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject, timer } from 'rxjs';
import { takeUntil, switchMap } from 'rxjs/operators';
import { BookService } from '../../services/book.service';
import { Book, BookPriceHistory } from '../../models/book.model';

@Component({
  selector: 'app-book-detail',
  templateUrl: './book-detail.component.html',
  styleUrls: ['./book-detail.component.scss']
})
export class BookDetailComponent implements OnInit, OnDestroy {
  book: Book | null = null;
  priceHistory: BookPriceHistory[] = [];
  isLoading = true;
  private destroy$ = new Subject<void>();

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private bookService: BookService
  ) {}

  ngOnInit(): void {
    this.route.paramMap.pipe(
      takeUntil(this.destroy$),
      switchMap(params => {
        const id = params.get('id')!;
        return this.bookService.getById(id);
      })
    ).subscribe({
      next: (book) => {
        this.book = book;
        
        // Load initial price history
        this.loadPriceHistory(book.id);
        
        // Start live polling for price history updates
        this.startLiveHistoryPolling(book.id);
        
        // Also poll the book itself to get live price updates
        this.startBookPolling(book.id);
        
        this.isLoading = false;
      },
      error: () => { this.isLoading = false; }
    });
  }

  loadPriceHistory(bookId: string): void {
    this.bookService.getPriceHistory(bookId, 30).pipe(
      takeUntil(this.destroy$)
    ).subscribe(history => {
      this.priceHistory = history;
      console.log(`📊 Loaded ${history.length} price history records`);
    });
  }

  /**
   * Poll price history every 5 seconds to update the chart live
   */
  private startLiveHistoryPolling(bookId: string): void {
    timer(5000, 5000).pipe(  // Wait 5s, then every 5s
      takeUntil(this.destroy$),
      switchMap(() => this.bookService.getPriceHistory(bookId, 30))
    ).subscribe(history => {
      this.priceHistory = history;
      console.log(`🔄 Chart updated with ${history.length} records`);
    });
  }

  /**
   * Poll book details every 5 seconds to update the price display
   */
  private startBookPolling(bookId: string): void {
    timer(5000, 5000).pipe(
      takeUntil(this.destroy$),
      switchMap(() => this.bookService.getById(bookId))
    ).subscribe(book => {
      this.book = book;
      console.log(`💰 Price updated: $${book.price}`);
    });
  }

  onBack(): void {
    this.router.navigate(['/books']);
  }

  onEdit(): void {
    if (!this.book) return;
    this.router.navigate(['/books', 'edit', this.book.id]);
  }

  onDelete(): void {
    if (!this.book) return;
    if (confirm(`Delete "${this.book.title}"?`)) {
      this.bookService.delete(this.book.id).subscribe(() => this.onBack());
    }
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }
}