import React, { useState } from 'react';
import Button from './Button';

export default function Counter() {
    const [counter, setCounter] = useState(0);

    function handleInc(): void {
        setCounter(counter + 1);
    }

    function handleReset(): void {
        setCounter(0);
    }

    const isResetDisabled: boolean = counter === 0;
    const isIncDisabled: boolean = counter === 5;

    const counterElement = document.getElementById("count");

    if (isIncDisabled) {
        if (counterElement != null) {
            counterElement.style.color = "red";
            counterElement.style.fontSize = "40px";
        }
    }

    if (isResetDisabled) {
        if (counterElement != null) {
            counterElement.style.color = "aqua";
            counterElement.style.fontSize = "34px";
        }
    }

    return (
        <div className="container">
            <p id="count">{counter}</p>
            <Button title="inc" callback={handleInc} disabled={isIncDisabled} />
            <Button title="reset" callback={handleReset} disabled={isResetDisabled} />
        </div>
    );
}