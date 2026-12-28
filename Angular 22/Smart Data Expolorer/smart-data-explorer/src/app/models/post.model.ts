export interface PostData{
    id: number;
    title: string;
    body: string;
    category: string;
    date: string;
}

export interface PostResponse{
    data: PostData[];
    nextCursor: string | null;
    hasMore: boolean;
}