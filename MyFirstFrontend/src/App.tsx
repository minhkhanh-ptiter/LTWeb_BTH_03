import { useEffect, useState } from 'react';
import { getMovies, addMovie } from './api/movieService';

function App() {
  const [movies, setMovies] = useState<any[]>([]);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    const data = await getMovies();
    setMovies(data);
  };

  return (
    <div>
      <h1>KCinema Movie List</h1>
      <ul>
        {movies.map(m => (
          <li key={m.id}>{m.title} - {m.genre}</li>
        ))}
      </ul>
    </div>
  );
}

export default App;