interface IButtonProps {
  title: string;
  callback: () => void;
}

export default function Button({ title, callback }: IButtonProps) {
  return (
    <button
      onClick={callback}
      className="text-[26px] rounded-[10%] m-[5px] bg-teal-200 border-2 border-aquamarine"
    >
      {title}
    </button>
  );
}