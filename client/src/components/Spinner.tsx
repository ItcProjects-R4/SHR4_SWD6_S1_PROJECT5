import './Spinner.css';

interface Props {
  size?: 'sm' | 'md' | 'lg';
  label?: string;
}

const Spinner = ({ size = 'md', label = 'جارٍ التحميل...' }: Props) => {
  return (
    <div className={`spinner-wrapper spinner-${size}`} role="status" aria-label={label}>
      <div className="spinner-ring">
        <div /><div /><div /><div />
      </div>
      {label && <span className="spinner-label">{label}</span>}
    </div>
  );
};

export default Spinner;
