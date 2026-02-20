export interface Book {
  id: string;
  title: string;
  isbn: string;
  price: number;
  genre: string;
  description: string;
  publishedAt: string;
  authorId: string;
  authorName: string;
  createdAt: string;
  updatedAt?: string;
}

export interface BookPriceHistory {
  id: string;
  bookId: string;
  oldPrice: number;
  newPrice: number;
  changePercent: number;
  recordedAt: string;
}

export interface CreateBookRequest {
  title: string;
  isbn: string;
  price: number;
  genre: string;
  description: string;
  publishedAt: string;
  authorId: string;
}
