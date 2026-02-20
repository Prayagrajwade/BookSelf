import { Component, OnInit } from '@angular/core';
import { AuthorService } from '../../services/author.service';
import { Author } from '../../models/author.model';

@Component({
  selector: 'app-author-list',
  templateUrl: './author-list.component.html',
  styleUrls: ['./author-list.component.scss']
})
export class AuthorListComponent implements OnInit {
  authors: Author[] = [];
  isLoading = true;

  constructor(private authorService: AuthorService) {}

  ngOnInit(): void {
    this.authorService.getAll().subscribe({
      next: (authors) => { this.authors = authors; this.isLoading = false; },
      error: () => { this.isLoading = false; }
    });
  }
}
