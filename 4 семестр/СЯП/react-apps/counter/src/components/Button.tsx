interface IButtonProps {
  title: string; 
  callback: () => void; 
  disabled?: boolean;
}

export default function Button({ title, callback, disabled = false }: IButtonProps) {
  return (
    <button onClick={callback} disabled={disabled}>
      {title}
    </button>
  );
}