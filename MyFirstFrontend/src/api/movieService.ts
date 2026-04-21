import axios from 'axios';

const API_BASE_URL = 'http://localhost:5215/api/Movies';

export const getMovies = async () => {
    const response = await axios.get(API_BASE_URL);
    return response.data;
};

export const addMovie = async (title: string, genre: string) => {
    const response = await axios.post(API_BASE_URL, { title, genre });
    return response.data;
};