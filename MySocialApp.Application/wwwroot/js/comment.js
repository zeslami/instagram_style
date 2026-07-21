
async function addComment(postId, content, parentCommentId = null) {
    const token = getAntiForgeryToken();

    const formData = new URLSearchParams();
    formData.append('postId', postId);
    formData.append('content', content);
    if (parentCommentId !== null) formData.append('parentCommentId', parentCommentId);

    const res = await fetch('/Comment/AddComment', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
            'RequestVerificationToken': token
        },
        body: formData.toString()
    });

    if (!res.ok) {
        const t = await res.text();
        throw new Error('AddComment failed: ' + t);
    }

    return await res.json();
}
