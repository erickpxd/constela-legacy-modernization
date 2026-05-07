function likePost(postId) {
    const token = document.body.dataset.token;

    const likeButton = document.querySelector(`button[onclick="likePost(${postId})"]`);
    const likeCount = document.querySelector(`#like-count-${postId}`);

    fetch(`${apiBaseUrl}/api/Posts/${postId}/like`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
    })
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            return response.json();
        })
        .then(data => {
            if (typeof data.newLikeCount !== "number" || typeof data.userHasLiked !== "boolean") {
                throw new Error("Resposta da API inesperada");
            }

            likeCount.textContent = data.newLikeCount;

            likeButton.classList.toggle("liked", data.userHasLiked);
            likeButton.classList.toggle("unliked", !data.userHasLiked);

            const heartIcon = likeButton.querySelector('i');
            heartIcon.classList.toggle('liked', data.userHasLiked);
        })
        .catch(error => {
            console.error('Erro ao curtir o post:', error);
        });
}
