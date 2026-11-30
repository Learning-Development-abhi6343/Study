import { Component, inject, OnInit, signal } from '@angular/core';
import { Shopping } from '../../Services/shopping';
import { PostService } from '../../Services/post-service';
import { Post } from '../../models/post';
import { httpResource } from '@angular/common/http';

@Component({
  imports: [],
  selector: 'app-contact',
  styleUrl: './contact.css',
  templateUrl: './contact.html',
})
export class Contact implements OnInit {
  ngOnInit(): void {
    // this.loadPosts();
  }

  postsResource = httpResource<Post[]>(() => this.postService.apiUrl);
  private shoppingService = inject(Shopping);

  private postService = inject(PostService);

  posts = signal<Post[]>([]);

  loadPosts() {
    // console.log(this.postService.getPosts());

    // this.postService.getPosts().subscribe(data => this.posts.set(data));
    this.postsResource.reload();
  }

  updatePost(post: Post) {
    const updatedPost = {
      ...post,
      title: 'Updated Title',
    }

    this.postService.updatePost(post.id, updatedPost).subscribe(data => {
      // this.posts.update(posts =>
      //   posts.map(item =>
      //     item.id == updatedPost.id ? updatedPost : item
      //   )
      // );
      this.postsResource.update(posts =>
        (posts ?? []).map(item =>
          item.id == updatedPost.id ? updatedPost : item
        )
      );
    });
  }

  deletePost(id: number) {
    // this.postService.deletePost(id).subscribe(() => {
    //   this.posts.update(data =>
    //     data.filter(item => item.id !== id)
    //   );
    // });
    this.postService.deletePost(id).subscribe(() => {
      this.postsResource.update(data =>
        (data ?? []).filter(item => item.id !== id)
      );
    });
  }

  createPost() {
    const newPost = {
      userId: 1,
      title: 'My New Post',
      body: 'This is my new post',
    }

    this.postService.addPost(newPost).subscribe(data => {
      // this.posts.update(posts => [data, ...posts]);
      this.postsResource.update(posts => [data, ...posts ?? []]);
    });
  }
}
