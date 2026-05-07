async function searchPosts(query, category) {
    console.log('Query:', query);
    console.log('Category:', category);

    const url = new URL(`${AppConstants.BaseHttpsUrl}/api/posts/search`);
    const params = new URLSearchParams();

    if (query) params.append('query', query);
    if (category) params.append('category', category);

    url.search = params.toString();

    const response = await fetch(url, {
        method: 'GET',
        headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
        }
    });

    const data = await response.json();

    if (response.ok) {
        return data;
    } else {
        console.error('Erro ao buscar posts:', data);
    }
}
