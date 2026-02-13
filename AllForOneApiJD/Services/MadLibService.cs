using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AllForOneApiJD.Services
{
    public class MadLibService
    {
        public string MadlibChoices(string name, string weirdObject, string action, string place)
        {
            return $"Last Tuesday, {name} woke up to a text that simply said: \"DO NOT OPEN THE {weirdObject}.\" " +
                   $"Naturally, {name} immediately opened it. " +
                   $"Inside was a tiny note written in glitter that read: \"Congratulations. You have been selected to begin {action}… professionally. " +
                   $"Report to {place} within 12 minutes or the pigeons will be informed.\" " +
                   $"So {name} sprinted to {place}, clutching the {weirdObject} like it was a priceless family heirloom (even though it smelled faintly of ranch dressing). " +
                   $"The moment they arrived, an alarm went off—WEE-OO WEE-OO—and a voice on the intercom shouted: " +
                   $"\"ATTENTION. WE HAVE A {action} SITUATION. REPEAT: {action} IS HAPPENING.\" " +
                   $"Everyone turned. Someone gasped. A toddler applauded. " +
                   $"Then {name} raised the {weirdObject} into the air and yelled, \"I DIDN’T CHOOSE THIS LIFE—THE {weirdObject} CHOSE ME!\" " +
                   $"The room fell silent. " +
                   $"A single dramatic squirrel nodded and said, \"Finally… the prophecy.\" " +
                   $"And that’s how {name} became the official {action} captain of {place}, sworn to protect the public from unnecessary chaos… " +
                   $"but unfortunately {name} is extremely talented at creating it. THE END.";
        }
    }
}