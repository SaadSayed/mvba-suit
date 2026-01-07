import {
    Breadcrumb,
    BreadcrumbItem,
    BreadcrumbDivider,
    BreadcrumbButton
} from '@fluentui/react-components';
import { Link, useNavigate, useNavigation } from "react-router-dom";

import { useLocation } from "react-router-dom";
import { replaceHyphensWithSpaces } from '../../../app/utilities/strings/replaceHyphensWithSpaces';
import { containsNumbers } from '../../../app/utilities/strings/containsNumbers';
import { removeTheLastLetterS } from '../../../app/utilities/strings/removeLastLetterS';
import { capitalizeTitle } from '../../../app/utilities/text/capitalizeTitle';
import { useEffect } from 'react';
import { truncateString } from '../../../app/utilities/text/truncateString';
import { useStore } from '../../../app/stores/store';

function assembleUrl(pathParts: string[], index: number): string {
    let url = '';
    for (let i = 1; i <= index; i++) {
        url += '/' + pathParts[i];
    }
    return `${url}`;
}
/**
 * This function is the url id overrides for specific paths.
 * It is used to override the label for specific paths that have a different label than the path.
 * For example, the claims-agents id follows a non-standard format, so we need to override the label.
 * @param pathParts Array of path parts from the URL.
 * @param index The index of the current path part.
 * @returns The overridden label if applicable, otherwise undefined.
 */
function urlIdOverrides(pathParts: string[], index: number) {
    // claims-agents id does not contain numbers, so we need to override the label
    if (pathParts[index - 1] === 'claims-agents') {
        return 'Claims Agent';
    }
}

function formatLabel(label: string, pathParts: string[], index: number) {
    if (containsNumbers(label) && pathParts[index - 1] === 'bankruptcy') {
        return 'Case';
    } else if (containsNumbers(label) && pathParts[index - 1] === 'suit') {
        return 'Case';
    } else if (containsNumbers(label) || urlIdOverrides(pathParts, index)) {
        return capitalizeTitle(
            removeTheLastLetterS(replaceHyphensWithSpaces(pathParts[index - 1]))
        );
    } else {
        return label;
    }
}

function determineMaxLength(size: 'small' | 'medium' | 'large'): number {
    switch (size) {
        case 'small':
            return 18;
        case 'medium':
            return 12;
        case 'large':
            return 8;
        default:
            return 0;
    }
}

/**
 *
 * @param param0 Add logic to show only is thing /letter/id has id.
 * @returns
 */
const Crumb = ({
  pathParts,
  index,
  currentPath,
}: {
  pathParts: string[];
  index: number;
  currentPath: string;
}) => {
  const { layoutStore } = useStore();
  const label = capitalizeTitle(replaceHyphensWithSpaces(pathParts[index]));
  const isLastCrumb = index === pathParts.length - 1;
  const url = assembleUrl(pathParts, index);
  const maxLength = determineMaxLength(layoutStore.fontSize);
  const text = truncateString(formatLabel(label, pathParts, index), maxLength);
  const navigate = useNavigate();

  return (
    <BreadcrumbItem key={url + currentPath}>
      <BreadcrumbButton
        current={isLastCrumb}
        href={url}
        onClick={(e) => {
          e.preventDefault();
          navigate(url);
        }}
      >
        {text}
        {!isLastCrumb && <BreadcrumbDivider />}
      </BreadcrumbButton>
    </BreadcrumbItem>
  );
};

const Default = () => {
  const location = useLocation();
  const pathParts = location.pathname.split('/');

  return (
    <Breadcrumb key={location.pathname} aria-label="Breadcrumb default example">
      {pathParts.map((part, index) => {
        if (index === 0) return null;
        return (
          <Crumb
            key={index + location.pathname} // ensure unique per URL
            pathParts={pathParts}
            index={index}
            currentPath={location.pathname} // force re-render
          />
        );
      })}
    </Breadcrumb>
  );
};

export default Default;

