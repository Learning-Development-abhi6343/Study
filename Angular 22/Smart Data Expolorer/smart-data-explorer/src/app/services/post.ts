import { inject, Service } from '@angular/core';
import { PostData, PostResponse } from '../models/post.model';
import { delay, map, Observable, of } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Service()
export class Post {
    // Generates 50 sample posts to simulate data received from a backend API.
    private posts: PostData[] = Array.from<unknown, PostData>({ length: 50 },
        (_, index) => {
            // Defines the categories assigned to the sample posts.
            const categories = [
                'Angular',
                'Technology',
                'Programming',
            ];

            // Generates a unique ID for each post.
            const id = index + 1;

            return <PostData>{
                // Generates post titles using predefined titles and unique post IDs.
                id,
                title: [
                    'Getting Started with Angular',
                    'Understanding TypeScript',
                    'Building Modern Web Applications',
                    'Angular Signals Explained',
                    'Working with REST APIs',
                ][index % 5] + ` - Part ${id}`,

                // Provides a sample description for each post.
                body: `Learn modern web development with practical examples. This is sample post number ${id}`,
                // Assigns categories to posts in a repeating sequence.
                category: categories[index % categories.length],
                // Generates a formatted date for each post.
                date: new Date(
                    2026,
                    9,
                    (index % 28) + 1)
                    .toLocaleDateString('en-Us',
                        {
                            month: 'short',
                            day: 'numeric',
                            year: 'numeric',
                        }
                    )
            }
        }
    );

    // Fetches posts based on the search keyword, cursor, and page size.
    getPosts(search: string = '', cursor: string | null = null, limit: number = 6): Observable<PostResponse> {
        // Converts the search keyword to lowercase and removes extra whitespace.
        const keyword = search.trim().toLowerCase();
        // Filters posts by matching the keyword against the title, body, and category.
        const filteredPosts = this.posts.filter(post => `${post.title} ${post.body} ${post.category}`.toLowerCase().includes(keyword));
        // Sets the starting index to zero for the first page.
        let startIndex = 0;
        if (cursor !== null) {
            // Finds the position of the post matching the supplied cursor.
            const cursorIndex = filteredPosts.findIndex((post, index) => post.id == Number(cursor));

            // Returns an empty response if the cursor cannot be found.
            if (cursorIndex === -1) {
                return of<PostResponse>({ data: [], nextCursor: null, hasMore: false, }).pipe(delay(400));
            }
            // Starts fetching records from the position immediately after the cursor.
            startIndex = cursorIndex + 1;
        }
        // Retrieves the requested number of posts starting from the calculated index.
        const data: PostData[] = filteredPosts.slice(startIndex, startIndex + limit);
        // Checks whether more records are available after the current page.
        const hasMore: boolean = startIndex + data.length < filteredPosts.length;
        // Uses the last post ID as the next cursor when more records are available.
        const nextCursor: string | null = hasMore && data.length > 0 ? String(data[data.length - 1].id) : null;
        // Creates the response object containing posts and pagination information.
        const response: PostResponse = { data, nextCursor, hasMore };
        // Returns the response as an Observable with a 400ms delay to simulate an asynchronous API request.
        return of<PostResponse>(response).pipe(delay(400));
    }

    private http: HttpClient = inject<HttpClient>(HttpClient);

    getPostTitles(): Observable<string[]> {
        return this.http.get<PostData[]>('/api/posts').pipe(
            // RxJS map transforms the emitted array, Array.map transforms each item
            map(posts => posts.map(p => p.title))
        );
    }

    // 'emissionIndex' is 0 for the first HTTP response, 1 for the second, etc.
    // this.posts$.pipe(
    //   map((posts, emissionIndex) => posts.map((post, itemIndex) => ({
    //     ...post,
    //     itemIndex
    //   })))
}
