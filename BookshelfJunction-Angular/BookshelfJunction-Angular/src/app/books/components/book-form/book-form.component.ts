import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { BookService } from '../../services/book.service';
import { AuthorService } from '../../../authors/services/author.service';
import { Author } from '../../../authors/models/author.model';

@Component({
  selector: 'app-book-form',
  templateUrl: './book-form.component.html',
  styleUrls: ['./book-form.component.scss']
})
export class BookFormComponent implements OnInit {
  bookForm: FormGroup;
  authors: Author[] = [];
  isEditMode = false;
  bookId: string | null = null;
  isSubmitting = false;
  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private bookService: BookService,
    private authorService: AuthorService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.bookForm = this.fb.group({
      title: ['', [Validators.required, Validators.maxLength(200)]],
      isbn: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(13)]],
      price: ['', [Validators.required, Validators.min(0.01)]],
      genre: ['', [Validators.required, Validators.maxLength(100)]],
      description: ['', [Validators.required, Validators.maxLength(2000)]],
      publishedAt: ['', Validators.required],
      authorId: ['', Validators.required]
    });
  }

  ngOnInit(): void {
    // Load authors
    this.authorService.getAll().subscribe(authors => {
      this.authors = authors;
    });

    // Check if edit mode
    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id && id !== 'new') {
        this.isEditMode = true;
        this.bookId = id;
        this.loadBook(id);
      }
    });
  }

  loadBook(id: string): void {
    this.bookService.getById(id).subscribe({
      next: (book) => {
        // Format date for input
        const publishedDate = book.publishedAt.split('T')[0];
        
        this.bookForm.patchValue({
          title: book.title,
          isbn: book.isbn,
          price: book.price,
          genre: book.genre,
          description: book.description,
          publishedAt: publishedDate,
          authorId: book.authorId
        });
      },
      error: (err) => {
        this.errorMessage = 'Failed to load book details.';
        console.error(err);
      }
    });
  }

  onSubmit(): void {
    if (this.bookForm.invalid) {
      this.bookForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessage = '';

    const formValue = this.bookForm.value;
    const bookData = {
      ...formValue,
      publishedAt: new Date(formValue.publishedAt).toISOString(),
      price: parseFloat(formValue.price)
    };

    const operation = this.isEditMode && this.bookId
      ? this.bookService.update(this.bookId, bookData)
      : this.bookService.create(bookData);

    operation.subscribe({
      next: () => {
        this.router.navigate(['/books']);
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Failed to save book. Please try again.';
        this.isSubmitting = false;
      }
    });
  }

  onCancel(): void {
    this.router.navigate(['/books']);
  }

  // Helper methods for validation messages
  getErrorMessage(fieldName: string): string {
    const control = this.bookForm.get(fieldName);
    if (!control || !control.errors || !control.touched) return '';

    if (control.errors['required']) return `${fieldName} is required`;
    if (control.errors['maxLength']) return `${fieldName} is too long`;
    if (control.errors['minLength']) return `${fieldName} is too short`;
    if (control.errors['min']) return `${fieldName} must be positive`;
    
    return 'Invalid value';
  }

  hasError(fieldName: string): boolean {
    const control = this.bookForm.get(fieldName);
    return !!(control && control.invalid && control.touched);
  }
}
